using System.Collections.Generic;
using AI_DETECT_GLUE.Models;
using AI_DETECT_GLUE.Repositories;

namespace AI_DETECT_GLUE.Controllers
{
    public class HistoryController
    {
        private readonly HistoryRepository _historyRepo;

        public HistoryController()
        {
            _historyRepo = new HistoryRepository();
        }

        public List<CycleRecord> Search(string resultFilter)
        {
            return _historyRepo.GetRecords(resultFilter);
        }

        public void ExportCsv(string filePath, IEnumerable<CycleRecord> records)
        {
            _historyRepo.ExportToCsv(filePath, records);
        }
    }
}
