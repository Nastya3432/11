using System;
using System.Collections.Generic;
namespace CommandExample
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
    public class TextEditor
    {
        public string Text { get; set; } = "";
        public string Clipboard { get; set; } = "";
        public void Copy()
        {
            Clipboard = Text;
            Console.WriteLine($"[Редактор] Текст '{Clipboard}' скопирован в буфер.");
        }
        public void Paste()
        {
            Text += Clipboard;
            Console.WriteLine($"[Редактор] Текст вставлен. Текущее состояние: '{Text}'");
        }
        public void SetText(string newText)
        {
            Text = newText;
        }
    }
    public class CopyCommand : ICommand
    {
        private TextEditor _editor;
        public CopyCommand(TextEditor editor) => _editor = editor;
        public void Execute() => _editor.Copy();
        public void Undo() => Console.WriteLine("[Undo] Копирование нельзя отменить (буфер не меняем).");
    }
    public class PasteCommand : ICommand
    {
        private TextEditor _editor;
        private string _previousText; 
        public PasteCommand(TextEditor editor) => _editor = editor;
        public void Execute()
        {
            _previousText = _editor.Text;
            _editor.Paste();
        }
        public void Undo()
        {
            _editor.SetText(_previousText);
            Console.WriteLine($"[Undo] Вставка отменена. Текст снова: '{_editor.Text}'");
        }
    }
    public class EditorInvoker
    {
        private readonly Stack<ICommand> _history = new Stack<ICommand>();
        private readonly Stack<ICommand> _redoStack = new Stack<ICommand>();
        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            _history.Push(command);
            _redoStack.Clear(); 
        }
        public void Undo()
        {
            if (_history.Count > 0)
            {
                ICommand command = _history.Pop();
                command.Undo();
                _redoStack.Push(command);
            }
            else Console.WriteLine("История пуста, нечего отменять.");
        }
        public void Redo()
        {
            if (_redoStack.Count > 0)
            {
                ICommand command = _redoStack.Pop();
                command.Execute();
                _history.Push(command);
            }
            else Console.WriteLine("Нет команд для повтора.");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            TextEditor editor = new TextEditor();
            EditorInvoker invoker = new EditorInvoker();
            editor.SetText("Привет");
            Console.WriteLine($"Начальный текст: {editor.Text}");
            invoker.ExecuteCommand(new CopyCommand(editor));
            invoker.ExecuteCommand(new PasteCommand(editor));
            invoker.ExecuteCommand(new PasteCommand(editor));
            Console.WriteLine("\n--- Нажимаем Ctrl+Z ---");
            invoker.Undo();
            Console.WriteLine("\n--- Нажимаем Ctrl+Y ---");
            invoker.Redo();
            Console.ReadKey();
        }
    }
}
