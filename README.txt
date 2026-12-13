COUCH CARDS - build steps (Windows PC)
1. Install Visual Studio with the UWP / Windows application development tools.
2. New project: "Blank App (Universal Windows)", C#, named exactly CouchCards.
3. NuGet: install Microsoft.UI.Xaml (2.8 or later).
4. In App.xaml, inside <Application>, add:
   <Application.Resources>
     <XamlControlsResources xmlns="using:Microsoft.UI.Xaml.Controls"/>
   </Application.Resources>
5. Replace MainPage.xaml and MainPage.xaml.cs with these files.
6. Add the Web folder to the project; set index.html Build Action = Content.
7. Copy the Assets PNGs over the template ones.
8. Set platform x64, run on PC, then test on Xbox in Developer Mode.
9. Project > Publish > Create App Packages (Microsoft Store), upload in Partner Center,
   and tick Xbox under device family availability.
You also need a privacy/support contact, screenshots, a description and an age rating as prompted.
