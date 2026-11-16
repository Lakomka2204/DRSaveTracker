using System.Reflection;

namespace DRSTCore
{
    public class RoomMapper
    {
        public RoomMapper()
        {
            localRoomRefs = [];
            roomDict = [];
            roomDict[0] = new string('-',12);
            var asm = Assembly.GetExecutingAssembly();
            using var stream = asm.GetManifestResourceStream("DRSTCore.Assets.rooms.csv");
            if (stream is null)
            {
                Console.WriteLine("Asset not found, will be using numbers");
                return;
            }
            using StreamReader reader = new(stream);
            reader.ReadLine();
            string? line;
            while((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                var fields = line.Split(',');
                if (fields.Length < 4)
                {
                    Console.WriteLine("Warn: line has less than 4 elements, line: {0}",line);
                    continue;
                }
                int id = int.Parse(fields[0]);
                int localId = int.Parse(fields[1]);
                string roomName = fields[3];
                roomDict[id] = roomName;
                localRoomRefs[localId] = id;
            }
        }
        ~RoomMapper()
        {
            roomDict.Clear();
            localRoomRefs.Clear();
        }
        private readonly Dictionary<int, string> roomDict;
        private readonly Dictionary<int, int> localRoomRefs;
        public string? GetRoomName(int chapter, int id)
        {
            if (id == 0)
                return roomDict.GetValueOrDefault(id);
            var globalId = id < 10000 
                ? id + 1 + (chapter * 10000)
                : id;
            if (!roomDict.ContainsKey(globalId) &&
                localRoomRefs.TryGetValue(id, out var localRefId))
                globalId = localRefId;
            return roomDict.GetValueOrDefault(globalId);
        }
    }
}
