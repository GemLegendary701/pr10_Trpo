using NoteManager;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using System.Text.Json;
using Microsoft.Win32;
using System.Text.Encodings.Web;

namespace pr10
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Note> Notes { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            Notes = new ObservableCollection<Note>();
            NotesListBox.ItemsSource = Notes;
        }
        private void NotesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Note selectedNote = null;
            if (NotesListBox.SelectedItem is Note)
            {
                selectedNote = (Note)NotesListBox.SelectedItem;
            }

            if (selectedNote != null)
            {
                TitleTextBox.Text = selectedNote.Title;
                ContentTextBox.Text = selectedNote.Content;

                foreach (ComboBoxItem item in CategoryComboBox.Items)
                {
                    if (item.Content.ToString() == selectedNote.Category)
                    {
                        CategoryComboBox.SelectedItem = item;
                        break;
                    }
                }
                string tagsLine = "";
                for (int i = 0; i < selectedNote.Tags.Count; i++)
                {
                    tagsLine += selectedNote.Tags[i];
                    if (i < selectedNote.Tags.Count - 1)
                    {
                        tagsLine += ", ";
                    }
                }
                TagsTextBox.Text = tagsLine;
            }
        }
        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleTextBox.Text;
            string content = ContentTextBox.Text;
            string category = "";

            if (CategoryComboBox.SelectedItem != null)
            {
                ComboBoxItem selectedCat = (ComboBoxItem)CategoryComboBox.SelectedItem;
                category = selectedCat.Content.ToString();
            }

            string tags = TagsTextBox.Text;

            NoteBuilder builder = new NoteBuilder();

            try
            {
                builder.SetTitle(title);
                builder.SetContent(content);
                builder.SetCategory(category);
                builder.SetTags(tags);
                Note newNote = builder.Build();
                Notes.Add(newNote);
                ClearInputFields();
                MessageBox.Show("Заметка успешно создана");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода");
            }
        }
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearInputFields();
            NotesListBox.SelectedItem = null;
        }
        private void ClearInputFields()
        {
            TitleTextBox.Text = "";
            ContentTextBox.Text = "";
            CategoryComboBox.SelectedItem = null;
            TagsTextBox.Text = "";
        }
        private void DuplicateButton_Click(object sender, RoutedEventArgs e)
        {
            if (NotesListBox.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите заметку из списка");
                return;
            }
            Note originalNote = (Note)NotesListBox.SelectedItem;
            Note copiedNote = originalNote.Clone();
            copiedNote.Title = copiedNote.Title + " (Копия)";
            Notes.Add(copiedNote);
            NotesListBox.SelectedItem = copiedNote;
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (NotesListBox.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите заметку для удаления");
                return;
            }

            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить эту заметку?", "Подтверждение", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                Note noteToDelete = (Note)NotesListBox.SelectedItem;
                Notes.Remove(noteToDelete);
                ClearInputFields();
            }
        }
        private void SaveToFileButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";
            saveFileDialog.Title = "Сохранить список заметок";

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    string jsonText = JsonSerializer.Serialize(Notes, new JsonSerializerOptions
                    {
                       WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    });
                    File.WriteAllText(saveFileDialog.FileName, jsonText);

                    MessageBox.Show("Заметки успешно сохранены");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка");
                }
            }
        }

        private void LoadFromFileButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";
            openFileDialog.Title = "Загрузить список заметок";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string jsonText = File.ReadAllText(openFileDialog.FileName);
                    ObservableCollection<Note> loadedNotes = JsonSerializer.Deserialize<ObservableCollection<Note>>(jsonText);

                    if (loadedNotes != null)
                    {
                        Notes.Clear();
                        foreach (Note note in loadedNotes)
                        {
                            Notes.Add(note);
                        }

                        ClearInputFields();
                        MessageBox.Show("Заметки успешно загружены");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке файла: " + ex.Message);
                }
            }
        }
    }
}