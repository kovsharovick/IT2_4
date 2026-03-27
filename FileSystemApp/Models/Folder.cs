using System.Collections.ObjectModel;
using System.Linq;

namespace FileSystemApp.Models
{
    public class Folder : FileSystemElement
    {
        public ObservableCollection<FileSystemElement> Elements { get; set; } = new ObservableCollection<FileSystemElement>();

        public Folder(string name, Folder parent)
        {
            Name = name;
            ParentFolder = parent;
        }

        public override FileSystemElementType ElementType => FileSystemElementType.Folder;

        public override long Size => Elements.Sum(e => e.Size);
    }
}