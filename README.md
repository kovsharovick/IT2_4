# FileSystemApp

## Описание

FileSystemApp — WPF приложение с архитектурой MVVM, моделирующее файловую систему.  
Позволяет создавать папки и файлы, перемещать и копировать их, отображает дерево элементов и уведомляет о действиях через события.

### Особенности

- Базовый абстрактный класс `FileSystemElement` с абстрактными свойствами `ElementType` и `Size`.
- Два наследника: `File` и `Folder`.
- Папки содержат список элементов, размер папки вычисляется автоматически.
- Статические методы `Move` и `Copy` с событиями уведомления.
- Полностью реализована MVVM архитектура.
- WPF интерфейс с `TreeView`.
- Вычисляемое свойство `Path` для отображения пути элемента.

## Структура проекта
FileSystemApp/
├─ Models/
│ ├─ FileSystemElement.cs
│ ├─ Folder.cs
│ └─ File.cs
├─ ViewModels/
│ ├─ BaseViewModel.cs
│ ├─ MainViewModel.cs
│ └─ RelayCommand.cs
├─ MainWindow.xaml
├─ MainWindow.xaml.cs
├─ App.xaml
├─ App.xaml.cs
└─ README.md

