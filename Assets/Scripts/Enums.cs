
public enum ItemID
{
    Desktop,
    Laptop,
    Pliers,
    Servers,
    Routers,
    Phones,
    Wifi
}

public struct ConnectionInfo
{
   public int WifiConnectedTo;
   public int desktopConnectedTo;
   public int laptopConnectedTo;
   public int serverConnectedTo;
   public int routerconnectedTo;
   public int phoneconnectedTo;
}

public struct SavedData
{
    public int minutes;
    public int seconds;
    public int level;
    public string profileName;
    public string saveDataID;
    public int isOccupied;
}

public struct TimeData
{
    public int minutes;
    public int seconds;
}
