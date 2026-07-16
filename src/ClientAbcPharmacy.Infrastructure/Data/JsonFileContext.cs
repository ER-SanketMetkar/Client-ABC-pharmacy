using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ClientAbcPharmacy.Infrastructure.Data
{
    /// <summary>
    /// Manages file read/write operations on JSON data files with thread safety.
    /// </summary>
    public class JsonFileContext
    {
        private readonly string _dataDirectory;
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();
        private readonly JsonSerializerOptions _serializerOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public JsonFileContext(string dataDirectory)
        {
            _dataDirectory = dataDirectory;
            if (!Directory.Exists(_dataDirectory))
            {
                Directory.CreateDirectory(_dataDirectory);
            }
        }

        private SemaphoreSlim GetLock(string fileName)
        {
            return _locks.GetOrAdd(fileName, _ => new SemaphoreSlim(1, 1));
        }

        /// <summary>
        /// Asynchronously reads a list of items from a JSON file.
        /// </summary>
        public async Task<List<T>> ReadListAsync<T>(string fileName)
        {
            var filePath = Path.Combine(_dataDirectory, fileName);
            var fileLock = GetLock(fileName);

            await fileLock.WaitAsync();
            try
            {
                if (!File.Exists(filePath))
                {
                    return new List<T>();
                }

                var json = await File.ReadAllTextAsync(filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<T>();
                }

                return JsonSerializer.Deserialize<List<T>>(json, _serializerOptions) ?? new List<T>();
            }
            finally
            {
                fileLock.Release();
            }
        }

        /// <summary>
        /// Asynchronously writes a list of items to a JSON file.
        /// </summary>
        public async Task WriteListAsync<T>(string fileName, List<T> data)
        {
            var filePath = Path.Combine(_dataDirectory, fileName);
            var fileLock = GetLock(fileName);

            await fileLock.WaitAsync();
            try
            {
                var json = JsonSerializer.Serialize(data, _serializerOptions);
                await File.WriteAllTextAsync(filePath, json);
            }
            finally
            {
                fileLock.Release();
            }
        }
    }
}
