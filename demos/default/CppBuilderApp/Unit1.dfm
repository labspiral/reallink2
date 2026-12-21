object Form1: TForm1
  Left = 0
  Top = 0
  BorderIcons = [biSystemMenu, biMinimize]
  BorderStyle = bsSingle
  Caption = 'RealLink2 - C++Builder'
  ClientHeight = 440
  ClientWidth = 700
  Color = clBtnFace
  Font.Charset = DEFAULT_CHARSET
  Font.Color = clWindowText
  Font.Height = -13
  Font.Name = 'Segoe UI'
  Font.Style = []
  Position = poScreenCenter
  TextHeight = 17
  object lblTitle: TLabel
    Left = 18
    Top = 14
    Width = 120
    Height = 20
    Caption = 'X-axis motion'
  end
  object lblConnection: TLabel
    Left = 430
    Top = 14
    Width = 252
    Height = 20
    Alignment = taRightJustify
    AutoSize = False
    Caption = 'Disconnected'
  end
  object btnConnect: TButton
    Left = 18
    Top = 42
    Width = 110
    Height = 32
    Caption = 'Connect'
    TabOrder = 0
    OnClick = btnConnectClick
  end
  object btnSubscribe: TButton
    Left = 136
    Top = 42
    Width = 110
    Height = 32
    Caption = 'Subscribe'
    Enabled = False
    TabOrder = 1
    OnClick = btnSubscribeClick
  end
  object btnDisconnect: TButton
    Left = 254
    Top = 42
    Width = 110
    Height = 32
    Caption = 'Disconnect'
    Enabled = False
    TabOrder = 2
    OnClick = btnDisconnectClick
  end
  object btnRequest: TButton
    Left = 372
    Top = 42
    Width = 110
    Height = 32
    Caption = 'Request'
    Enabled = False
    TabOrder = 3
    OnClick = btnRequestClick
  end
  object commandPanel: TGroupBox
    Left = 18
    Top = 86
    Width = 664
    Height = 108
    Caption = 'Command'
    TabOrder = 4
    object lblCommand: TLabel
      Left = 16
      Top = 33
      Width = 130
      Height = 18
      Caption = 'motion/x/cmd'
    end
    object lblMoveTo: TLabel
      Left = 158
      Top = 33
      Width = 68
      Height = 18
      Caption = 'Move to'
    end
    object editTarget: TEdit
      Left = 228
      Top = 29
      Width = 292
      Height = 25
      TabOrder = 0
      Text = '100'
    end
    object btnPublish: TButton
      Left = 538
      Top = 25
      Width = 110
      Height = 32
      Caption = 'Publish'
      Enabled = False
      TabOrder = 1
      OnClick = btnPublishClick
    end
    object lblCommandId: TLabel
      Left = 16
      Top = 71
      Width = 130
      Height = 18
      Caption = 'Command ID'
    end
    object editCommandId: TEdit
      Left = 158
      Top = 67
      Width = 490
      Height = 25
      ReadOnly = True
      TabOrder = 2
    end
  end
  object valuesPanel: TGroupBox
    Left = 18
    Top = 205
    Width = 664
    Height = 192
    Caption = 'Latest values'
    TabOrder = 5
    object autoRead: TCheckBox
      Left = 420
      Top = 27
      Width = 110
      Height = 22
      Caption = 'Auto read'
      Checked = True
      State = cbChecked
      TabOrder = 0
    end
    object btnRead: TButton
      Left = 538
      Top = 22
      Width = 110
      Height = 32
      Caption = 'Read'
      Enabled = False
      TabOrder = 1
      OnClick = btnReadClick
    end
    object lblState: TLabel
      Left = 16
      Top = 65
      Width = 130
      Height = 18
      Caption = 'motion/x/state'
    end
    object editState: TEdit
      Left = 158
      Top = 61
      Width = 490
      Height = 25
      ReadOnly = True
      TabOrder = 2
    end
    object lblPosition: TLabel
      Left = 16
      Top = 100
      Width = 130
      Height = 18
      Caption = 'motion/x/position'
    end
    object editPosition: TEdit
      Left = 158
      Top = 96
      Width = 490
      Height = 25
      ReadOnly = True
      TabOrder = 3
    end
    object lblResult: TLabel
      Left = 16
      Top = 134
      Width = 130
      Height = 18
      Caption = 'motion/x/result'
    end
    object memoResult: TMemo
      Left = 158
      Top = 130
      Width = 490
      Height = 48
      ReadOnly = True
      ScrollBars = ssVertical
      TabOrder = 4
    end
  end
  object lblHint: TLabel
    Left = 18
    Top = 407
    Width = 664
    Height = 23
    AutoSize = False
    Caption = 'Start CSharpServiceApp, then connect and subscribe.'
  end
  object displayTimer: TTimer
    Enabled = False
    Interval = 100
    OnTimer = displayTimerTimer
    Left = 564
    Top = 37
  end
end
