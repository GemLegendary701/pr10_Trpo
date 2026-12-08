using System.Collections.Generic;

namespace NoteManager
{
    public class Note
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string Category { get; set; }
        public List<string> Tags { get; set; }

        public Note()
        {
            Tags = new List<string>();
        }

        public Note Clone()
        {
            Note copy = new Note();
            copy.Title = this.Title;
            copy.Content = this.Content;
            copy.Category = this.Category;
            copy.Tags = new List<string>();
            foreach (string tag in this.Tags)
            {
                copy.Tags.Add(tag);
            }

            return copy;
        }
    }
}