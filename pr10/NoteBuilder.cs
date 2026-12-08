using System;
using System.Collections.Generic;

namespace NoteManager
{
    public class NoteBuilder
    {
        private Note _note = new Note();
        public void Reset()
        {
            _note = new Note();
        }

        public void SetTitle(string title)
        {
            _note.Title = title;
        }

        public void SetContent(string content)
        {
            _note.Content = content;
        }

        public void SetCategory(string category)
        {
            _note.Category = category;
        }

        public void SetTags(string tagsLine)
        {
            _note.Tags.Clear();
            if (!string.IsNullOrWhiteSpace(tagsLine))
            {
                string[] tags = tagsLine.Split(',');
                foreach (string tag in tags)
                {
                    string trimmedTag = tag.Trim();
                    if (trimmedTag != "")
                    {
                        _note.Tags.Add(trimmedTag);
                    }
                }
            }
        }
        public Note Build()
        {
            if (string.IsNullOrWhiteSpace(_note.Title))
            {
                throw new Exception("Заголовок заметки не может быть пустым");
            }
            if (string.IsNullOrWhiteSpace(_note.Content))
            {
                throw new Exception("Содержимое заметки не может быть пустым");
            }

            return _note;
        }
    }
}