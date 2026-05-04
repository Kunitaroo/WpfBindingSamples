using System.ComponentModel;
using System.Windows.Input;

namespace Step01_HelloBinding;

public class MainViewModel : INotifyPropertyChanged
{
    // ===== 通知の仕組み =====
    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notify(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    // ===== プロパティ =====

    // テキストボックスの入力値
    private string _inputText = "";
    public string InputText
    {
        get => _inputText;
        set
        {
            _inputText = value;
            Notify(nameof(InputText));
            Notify(nameof(DisplayText)); // 表示テキストも連動して更新
        }
    }

    // ラベルに表示する加工済みテキスト
    public string DisplayText =>
        string.IsNullOrEmpty(_inputText)
            ? "（まだ入力されていません）"
            : $"入力された文字：{_inputText}";

    // ボタン押下後のメッセージ
    private string _message = "ボタンを押してください";
    public string Message
    {
        get => _message;
        set { _message = value; Notify(nameof(Message)); }
    }

    // ===== コマンド =====
    public ICommand ClickCommand { get; }

    public MainViewModel()
    {
        ClickCommand = new RelayCommand(
            execute: () => Message = $"「{InputText}」が送信されました！",
            canExecute: () => !string.IsNullOrEmpty(InputText) // 入力がないとボタンがグレーアウト
        );
    }
}