object Form1: TForm1
  Left = 0
  Top = 0
  Caption = 'Demo for REALLINK2 - (c)SpiralLAB'
  ClientHeight = 511
  ClientWidth = 912
  Color = clBtnFace
  Font.Charset = DEFAULT_CHARSET
  Font.Color = clWindowText
  Font.Height = -12
  Font.Name = 'Segoe UI'
  Font.Style = []
  TextHeight = 15
  object btnConnect: TButton
    Left = 8
    Top = 8
    Width = 100
    Height = 32
    Caption = 'Connect'
    TabOrder = 0
    OnClick = btnConnectClick
  end
  object btnDisconnect: TButton
    Left = 8
    Top = 46
    Width = 100
    Height = 32
    Caption = 'Disconnect'
    TabOrder = 1
    OnClick = btnDisconnectClick
  end
  object btnPublish: TButton
    Left = 8
    Top = 84
    Width = 100
    Height = 32
    Caption = 'Write value'
    TabOrder = 2
    OnClick = btnPublishClick
  end
  object btnReadValue: TButton
    Left = 8
    Top = 122
    Width = 100
    Height = 32
    Caption = 'Read value'
    TabOrder = 3
    OnClick = btnReadValueClick
  end
  object btnPublishResponse: TButton
    Left = 8
    Top = 160
    Width = 100
    Height = 32
    Caption = 'Request Service'
    TabOrder = 4
    WordWrap = True
    OnClick = btnPublishResponseClick
  end
  object Memo1: TMemo
    Left = 128
    Top = 8
    Width = 776
    Height = 495
    ScrollBars = ssBoth
    TabOrder = 5
  end
end
