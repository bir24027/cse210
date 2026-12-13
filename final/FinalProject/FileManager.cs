using Microsoft.VisualBasic.ApplicationServices;

public class FileManager
{
    public FileManager()
    {
        
    }
    public void Save(string saveLocation,UserData userData)
    {
        string saveData = userData.GetSaveString();
        using (StreamWriter saveFile = new StreamWriter(saveLocation))
        {
            saveFile.Write(saveData);
        } 
    }
    public UserData Load(string loadLocation)
    {
        string [] saveData = File.ReadAllLines(loadLocation);
        UserData userData = new UserData(saveData);
        return userData;

    }
    public string GetFilter()
    {
        return "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
    }



}