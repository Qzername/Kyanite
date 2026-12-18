using CommunityToolkit.Mvvm.ComponentModel;
using Kyanite.Database;

namespace Kyanite.Modules.Default.Note;

public partial class NoteViewModel(ComponentInformation moduleInformation) : Module(moduleInformation)
{
	[Synchronize]
	[ObservableProperty]
	string _text = string.Empty;
}
