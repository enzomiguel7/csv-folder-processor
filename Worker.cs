using Microsoft.Extensions.Options;
using System.IO;

namespace CsvFolderProcessor;

public class Worker(ILogger<Worker> logger, IOptions<WatchOptions> options) : BackgroundService
{
   protected override async Task ExecuteAsync(CancellationToken stoppingToken)
   {
      var FolderWatched = options.Value.FolderWatched;
      ArgumentNullException.ThrowIfNullOrWhiteSpace(options.Value.FolderWatched);

      logger.LogInformation($"Watching folder: {FolderWatched} 👀");

      FileSystemWatcher watcher = new FileSystemWatcher(options.Value.FolderWatched);

      watcher.NotifyFilter = NotifyFilters.LastAccess | NotifyFilters.LastWrite
          | NotifyFilters.FileName;

      watcher.Created += OnCreated;
      watcher.Filter = "*.csv";
      watcher.EnableRaisingEvents = true;

      await Task.Delay(
          Timeout.Infinite,
          stoppingToken);
   }

   private void OnCreated(object sender, FileSystemEventArgs e)
   {
      try
      {
         FileInfo file = new FileInfo(e.FullPath);

         if (!file.Exists)
         {
            logger.LogInformation("File not found");
            return;
         }

         CsvValidator validator = new CsvValidator(file);
         bool isFileValid = validator.Validate();

         MoveFile mover = new MoveFile(file, isFileValid, options, validator.Errors);
         mover.Move();
      }
      catch(Exception ex)
      {
         logger.LogError(ex, "Failed to process {Path}", e.FullPath);
      }
    }
}