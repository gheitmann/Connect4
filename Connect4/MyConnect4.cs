#region Copyright (C) 2005-2010 Team MediaPortal

/* 
 *	Copyright (C) 2005-2010 Team MediaPortal
 *	http://www.team-mediaportal.com
 *
 *  This Program is free software; you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation; either version 2, or (at your option)
 *  any later version.
 *   
 *  This Program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 *  GNU General Public License for more details.
 *   
 *  You should have received a copy of the GNU General Public License
 *  along with GNU Make; see the file COPYING.  If not, write to
 *  the Free Software Foundation, 675 Mass Ave, Cambridge, MA 02139, USA. 
 *  http://www.gnu.org/copyleft/gpl.html
 *
 */

#endregion

using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

using MediaPortal.GUI.Library;
using Action = MediaPortal.GUI.Library.Action;
using MediaPortal.Dialogs;
using MediaPortal.Util;
using MediaPortal.Utils;
using MediaPortal.Configuration;

namespace Connect4
{
  [PluginIcons("Connect4.connect4.png", "Connect4.connect4Disabled.png")]
  public class Connect4GUI : GUIWindow, ISetupForm
  {
    #region enums

    private enum Level
    {
      Easy = 0,
      Medium = 1,
      Hard = 2
    }

    private enum Mode
    {
      PlayerVsComputer = 0,
      PlayerVsPlayer = 1
    }

    private enum SkinControlIDs
    {
      BTN_START = 2,
      BTN_MODE = 3,
      BTN_LEVEL = 4,
      BTN_SOUND = 5,
      BTN_WHAT_IS_THIS = 6,
    }

    #endregion

    #region SkinControl

    [SkinControlAttribute((int)SkinControlIDs.BTN_START)]
    protected GUIButtonControl btnStart = null;
    [SkinControlAttribute((int)SkinControlIDs.BTN_MODE)]
    protected GUIButtonControl btnMode = null;
    [SkinControlAttribute((int)SkinControlIDs.BTN_LEVEL)]
    protected GUIButtonControl btnLevel = null;
    [SkinControlAttribute((int)SkinControlIDs.BTN_SOUND)]
    protected GUICheckButton btnSound = null;
    [SkinControlAttribute((int)SkinControlIDs.BTN_WHAT_IS_THIS)]
    protected GUIButtonControl btnWhatsThis = null;

    #endregion

    #region Private variables

    Level _currentLevel = Level.Easy;
    Mode _currentMode = Mode.PlayerVsComputer;
    bool _soundOn = true;

    int AI = 5;

    int Player = 0;
    int round = 0;

    int wait = 0;

    private static OnActionHandler ah;

    private System.Windows.Forms.Timer _Game = new System.Windows.Forms.Timer();

    private Engine gameEngine;

    #endregion

    #region ISetupForm Members

    // Returns the name of the plugin which is shown in the plugin menu 
    public string PluginName()
    {
      return "Connect4";
    }

    // Returns the description of the plugin is shown in the plugin menu 
    public string Description()
    {
      return "Connect4";
    }

    // Returns the author of the plugin which is shown in the plugin menu 
    public string Author()
    {
      return "Mark Koenig 2008 (kroko)";
    }

    // show the setup dialog 
    public void ShowPlugin()
    {
      MessageBox.Show("Nothing to configure, this is just an example");
    }

    // Indicates whether plugin can be enabled/disabled 
    public bool CanEnable()
    {
      return true;
    }

    // get ID of windowplugin belonging to this setup 
    public int GetWindowId()
    {
      return 22031969;
    }

    // Indicates if plugin is enabled by default; 
    public bool DefaultEnabled()
    {
      return true;
    }

    // indicates if a plugin has its own setup screen 
    public bool HasSetup()
    {
      return false;
    }

    /// <summary> 
    /// If the plugin should have its own button on the main menu of MediaPortal then it 
    /// should return true to this method, otherwise if it should not be on home 
    /// it should return false 
    /// </summary> 
    /// <param name="strButtonText">text the button should have</param> 
    /// <param name="strButtonImage">image for the button, or empty for default</param> 
    /// <param name="strButtonImageFocus">image for the button, or empty for default</param> 
    /// <param name="strPictureImage">subpicture for the button or empty for none</param> 
    /// <returns>true : plugin needs its own button on home 
    /// false : plugin does not need its own button on home</returns> 

    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = Connect4.GUILocalizeStrings.Get(0);
      strButtonImage = String.Empty;
      strButtonImageFocus = String.Empty;
      strPictureImage = "hover_my connect4.png";
      return true;
    }

    #endregion

    #region Overrides

    public override int GetID
    {
      get
      {
        return 22031969;
      }
      set
      {
        base.GetID = value;
      }
    }

    public override bool Init()
    {
      bool result = Load(GUIGraphicsContext.Skin + @"\MyConnect4.xml");
      if (ah == null) ah = new OnActionHandler(OnAction2);

      return result;
    }

    public override bool OnMessage(GUIMessage message)
    {
      return base.OnMessage(message);
    }

    protected override void OnPageLoad()
    {
      GUIPropertyManager.SetProperty("#currentmodule", "Connect4");

      Connect4.GUILocalizeStrings.Load(GUILocalizeStrings.CurrentLanguage());

      _Game.Interval = 300;
      _Game.Tick += new EventHandler(_Game_Tick);
      _Game.Start();

      Player = 0;

      GUIPropertyManager.SetProperty("#Status", " ");

      GUIGraphicsContext.OnNewAction -= ah;
      GUIGraphicsContext.OnNewAction += ah;

      base.OnPageLoad();

      this.gameEngine = null;
      this.gameEngine = new Engine(7, 6, 4);

      Drawfield();

      // set localized labels for static controls
      GUIPropertyManager.SetProperty("#header_label", Connect4.GUILocalizeStrings.Get(0)); // MyConnect
      GUIControl.SetControlLabel(GetID, (int)SkinControlIDs.BTN_START, Connect4.GUILocalizeStrings.Get(1)); // New Game
      GUIControl.SetControlLabel(GetID, (int)SkinControlIDs.BTN_SOUND, Connect4.GUILocalizeStrings.Get(9)); // Sounds
      GUIControl.SetControlLabel(GetID, (int)SkinControlIDs.BTN_WHAT_IS_THIS, Connect4.GUILocalizeStrings.Get(31)); // What is MyConnect?

      UpdateButtonStates();
    }

    protected override void OnPageDestroy(int new_windowId)
    {
      _Game.Stop();
      _Game.Tick -= new EventHandler(_Game_Tick);
    }

    protected override void OnClicked(int controlId, GUIControl control, MediaPortal.GUI.Library.Action.ActionType actionType)
    {
      if (control == btnStart)
        OnBtnStart();
      else if (control == btnLevel)
        OnBtnLevel();
      else if (control == btnMode)
        OnBtnMode();
      else if (control == btnSound)
        OnBtnSound();
      else if (control == btnWhatsThis)
        OnBtnWhatsThis();

      if ((Player == 1) | (Player == 2 && _currentMode == Mode.PlayerVsPlayer))
      {

        if ((controlId >= 301) && (controlId <= 307))
        {
          //which button has clicked ?
          int col = controlId - 301;

          PlayerClick(col);
          wait = 2;
        }
      }
      base.OnClicked(controlId, control, actionType);
    }

    protected override void OnShowContextMenu()
    {
      base.OnShowContextMenu();
    }

    #endregion

    #region Implementation

    private void OnBtnStart()
    {
      //start game
      if (Player != 0)
        return;
      if (wait != 0)
        return;

      Player = 1;
      round = 0;
      GUIPropertyManager.SetProperty("#Status", " ");

      this.gameEngine = null;
      this.gameEngine = new Engine(7, 6, 4);

      Drawfield();

      wait = 2;
      GUIControl.FocusControl(GetID, 15);

      UpdateButtonStates();
    }

    private void OnBtnLevel()
    {
      //Choose level for the game
      if (Player != 0)
        return;

      switch (_currentLevel)
      {
        case Level.Easy:
          _currentLevel = Level.Medium;
          break;
        case Level.Medium:
          _currentLevel = Level.Hard;
          break;
        case Level.Hard:
          _currentLevel = Level.Easy;
          break;
      }

      UpdateButtonStates();
    }

    private void OnBtnMode()
    {
      //Choose mode for the game
      if (Player != 0)
        return;

      switch (_currentMode)
      {
        case Mode.PlayerVsComputer:
          _currentMode = Mode.PlayerVsPlayer;
          break;
        case Mode.PlayerVsPlayer:
          _currentMode = Mode.PlayerVsComputer;
          break;
      }

      UpdateButtonStates();
    }

    private void OnBtnSound()
    {
      _soundOn = btnSound.Selected;
      UpdateButtonStates();
    }

    private void OnBtnWhatsThis()
    {
      GUIDialogText dlg = (GUIDialogText)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_TEXT);
      dlg.SetHeading(Connect4.GUILocalizeStrings.Get(31)); // help dialog heading
      dlg.SetText(Connect4.GUILocalizeStrings.Get(32)); // help dialog text
      dlg.DoModal(GetID);
    }

    private void OnRenderSound(string strFilePath)
    {
      if (_soundOn)
      {
        MediaPortal.Util.Utils.PlaySound(strFilePath, false, true);
      }
    }

    private void UpdateButtonStates()
    {
      // enable/disable buttons
      btnSound.Selected = _soundOn;
      btnStart.Disabled = (Player != 0);
      btnLevel.Disabled = ((Player != 0) || (_currentMode == Mode.PlayerVsPlayer));
      btnMode.Disabled = (Player != 0);

      // refresh label for btnLevel
      string strLine = Connect4.GUILocalizeStrings.Get(10); // Level:
      switch (_currentLevel)
      {
        case Level.Easy:
          strLine += Connect4.GUILocalizeStrings.Get(11); // easy
          AI = 3;
          break;
        case Level.Medium:
          strLine += Connect4.GUILocalizeStrings.Get(12); // medium
          AI = 5;
          break;
        case Level.Hard:
          strLine += Connect4.GUILocalizeStrings.Get(13); // difficult
          AI = 8;
          break;
      }
      GUIControl.SetControlLabel(GetID, btnLevel.GetID, strLine);

      // refresh label for btnMode
      strLine = Connect4.GUILocalizeStrings.Get(20); // Mode: Play vs
      switch (_currentMode)
      {
        case Mode.PlayerVsComputer:
          strLine += Connect4.GUILocalizeStrings.Get(21); // Comp
          break;
        case Mode.PlayerVsPlayer:
          strLine += Connect4.GUILocalizeStrings.Get(22); // Player
          break;
      }
      GUIControl.SetControlLabel(GetID, btnMode.GetID, strLine);
    }

    #endregion

    #region Actions
    public override void OnAction(Action action)
    {
      base.OnAction(action);
    }
    public void OnAction2(Action action)
    {

      if (GUIWindowManager.ActiveWindowEx == (int)GUIWindow.Window.WINDOW_DIALOG_MENU) return;

      //string t = action.wID.ToString();
      //GUIPropertyManager.SetProperty("#Round", t);

      if ((Player == 1) | (Player == 2 && _currentMode == Mode.PlayerVsPlayer))
      {
        switch (action.wID)
        {
          case Action.ActionType.ACTION_MOVE_LEFT:

            break;
          case Action.ActionType.ACTION_MOVE_RIGHT:

            break;
          case Action.ActionType.ACTION_SELECT_ITEM:

            break;
          default:
            break;
        }
      }
    }
    #endregion

    public override void Dispose()
    {
      base.Dispose();
      _Game.Stop();
      _Game.Tick -= new EventHandler(_Game_Tick);
    }

    private void Drawfield()
    {   // draw all fields

      int[,] Myboard = gameEngine.getBoard();

      for (int i = 0; i < 7; i++)
      {
        for (int j = 0; j < 6; j++)
        {
          string prop = "#Con_" + (6 - j) + "_" + (i + 1);

          if (Myboard[i, j] == 2)
            GUIPropertyManager.SetProperty(prop, "MyConn4Wh.png");
          if (Myboard[i, j] == 0)
            GUIPropertyManager.SetProperty(prop, "MyConn4Ye.png");
          if (Myboard[i, j] == 1)
            GUIPropertyManager.SetProperty(prop, "MyConn4Rd.png");
          if (Myboard[i, j] > 2)
            GUIPropertyManager.SetProperty(prop, "MyConn4Gr.png");
        }
      }
    }

    private void PlayerClick(int droppos)
    {
      Point pos = gameEngine.makeMove(Player - 1, droppos);
      if (pos.Y >= 0)
      {
        if (Player == 1) round++;
        Drawfield();
        OnRenderSound("MyConnect4_klick.wav");

        if (gameEngine.isWinner(Player - 1) == true)
        {
          int tmp = Player;
          String whoWon = String.Empty;
          switch (_currentMode)
          {
            case Mode.PlayerVsComputer:
              if (tmp == 1)
              {
                whoWon = Connect4.GUILocalizeStrings.Get(2) + // Player
                         " " +
                         Connect4.GUILocalizeStrings.Get(3); // wins the game!
              }
              else
              {
                whoWon = Connect4.GUILocalizeStrings.Get(21) + // Computer
                         " " +
                         Connect4.GUILocalizeStrings.Get(3); // wins the game!
              }
              break;
            case Mode.PlayerVsPlayer:
              whoWon = Connect4.GUILocalizeStrings.Get(2) + // Player
                       " " + tmp + " " +
                       Connect4.GUILocalizeStrings.Get(3); // wins the game!
              break;
          }
          GUIPropertyManager.SetProperty("#Status", whoWon);
          Player = 0;
          UpdateButtonStates();
          gameEngine.getState().flashit(3);
          Drawfield();
        }
        if (gameEngine.isTie() == true)
        {
          GUIPropertyManager.SetProperty("#Status", Connect4.GUILocalizeStrings.Get(4)); // Nobody wins the game ! Its a draw !
          Player = 0;
          UpdateButtonStates();
          GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
        }
        NextPlayer();
      }

      Drawfield();
    }

    private void NextPlayer()
    {
      if (Player != 0)
      {
        Player = Player + 1;
        if (Player > 2)
          Player = 1;
      }
    }

    void _Game_Tick(object sender, EventArgs e)
    {
      //display status of the game
      if (Player == 0)
        GUIPropertyManager.SetProperty("#Player", Connect4.GUILocalizeStrings.Get(6)); // GAME OVER
      if (Player == 1)
        GUIPropertyManager.SetProperty("#Player", Connect4.GUILocalizeStrings.Get(2) + " 1"); // PLAYER 1
      if (Player == 2)
        GUIPropertyManager.SetProperty("#Player", Connect4.GUILocalizeStrings.Get(2) + " 2"); // PLAYER 2
      GUIPropertyManager.SetProperty("#Round", Connect4.GUILocalizeStrings.Get(5) + round); // Round: 


      //wait time
      if (wait > 0)
      {
        wait = wait - 1;
      }

      if (Player == 2 && _currentMode == Mode.PlayerVsComputer && wait == 0)
      {
        Point pos = gameEngine.computerMove(1, AI);
        if (pos.Y >= 0)
        {
          wait = 2;
          //round++;
          Drawfield();
          OnRenderSound("MyConnect4_klick.wav");


          if (gameEngine.isWinner(Player - 1) == true)
          {
            String whoWon = String.Empty;
            switch (_currentMode)
            {
              case Mode.PlayerVsComputer:
                whoWon = Connect4.GUILocalizeStrings.Get(21) + // Computer
                         " " +
                         Connect4.GUILocalizeStrings.Get(3); // wins the game!
                break;
              case Mode.PlayerVsPlayer:
                whoWon = Connect4.GUILocalizeStrings.Get(2) + // Player
                         " 2 " +
                         Connect4.GUILocalizeStrings.Get(3); // wins the game!
                break;
            }
            GUIPropertyManager.SetProperty("#Status", whoWon);
            gameEngine.getState().flashit(3);
            Drawfield();
            Player = 0;
            UpdateButtonStates();
          }
          if (gameEngine.isTie() == true)
          {
            GUIPropertyManager.SetProperty("#Status", Connect4.GUILocalizeStrings.Get(4)); // Nobody wins the game ! Its a draw !
            Player = 0;
            UpdateButtonStates();
          }
          NextPlayer();
        }
        Drawfield();

      }
    }
  }
}