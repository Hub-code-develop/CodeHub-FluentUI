namespace FluentAvalonia.UI.Controls;

// 从 TioUi.Common 移植，加 FA 前缀避免与 MChub 引用的原 TioUi 程序集冲突。
public enum FADialogMode { Info, Warning, Error, Question, None, Success }
public enum FADialogButton { None, OK, OKCancel, YesNo, YesNoCancel }
public enum FADialogResult { Cancel, No, None, OK, Yes }
