namespace LogHound.Core
{    
    public class LogEntry
    {
        public string Ip {get;set;} = null!;
        public DateTimeOffset Time {get;set;}
        public string Method {get;set;} = null!;
        public string Path {get;set;} = null!;
        public int Status {get;set;}
    }
}