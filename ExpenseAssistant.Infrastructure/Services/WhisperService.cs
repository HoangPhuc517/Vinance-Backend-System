using Microsoft.Extensions.Logging;
using Whisper.net;
using NAudio.Wave;
using Microsoft.AspNetCore.Http;

namespace ExpenseAssistant.Infrastructure.Services
{
	public class WhisperService : IWhisperService
	{
		private readonly string _modelPath;
		private static readonly object _lockObject = new object();
		private static WhisperFactory? _cachedFactory;

		public WhisperService(IOptions<WhisperOptions> options)
		{
			_modelPath = options.Value.ModelPath;
		}

		public async Task<string> TranscribeAsync(string filePath)
		{
			if (string.IsNullOrWhiteSpace(filePath))
				throw new BaseException(StatusCodes.Status400BadRequest,"File path cannot be null or empty");

			if (!File.Exists(filePath))
				throw new BaseException(StatusCodes.Status404NotFound, $"Audio file not found: {filePath}");

			if (!File.Exists(_modelPath))
				throw new BaseException(StatusCodes.Status404NotFound, $"Whisper model file not found: {_modelPath}");

			try
			{
				var factory = GetOrCreateFactory();
				using var processor = factory.CreateBuilder()
					.WithLanguage("vi")
					.Build();

				var sb = new StringBuilder();

				await using var fileStream = File.OpenRead(filePath);
				
				await foreach (var result in processor.ProcessAsync(fileStream))
				{
					sb.Append(result.Text);
				}

				var transcription = sb.ToString().Trim();
				
				return transcription;
			}
			catch (Exception ex)
			{
				
				if (ex.Message.Contains("RIFF header") || ex.Message.Contains("Invalid"))
				{
					return await TranscribeWithAlternativeMethod(filePath);
				}
				
				throw;
			}
		}

		private async Task<string> TranscribeWithAlternativeMethod(string filePath)
		{
			try
			{
				var convertedFilePath = await ConvertTo16kHzAsync(filePath);
				var shouldDeleteTempFile = convertedFilePath != filePath;

				try
				{
					var factory = GetOrCreateFactory();
					using var processor = factory.CreateBuilder()
						.WithLanguage("vi")
						.Build();

					var sb = new StringBuilder();

					await using var fileStream = File.OpenRead(convertedFilePath);
					await foreach (var result in processor.ProcessAsync(fileStream))
					{
						sb.Append(result.Text);
					}

					var transcription = sb.ToString().Trim();
					return transcription;
				}
				finally
				{
					if (shouldDeleteTempFile && File.Exists(convertedFilePath))
					{
							File.Delete(convertedFilePath);
					}
				}
			}
			catch (Exception ex)
			{
				throw new BaseException(StatusCodes.Status400BadRequest, $"Unable to transcribe audio file. {ex.Message}");
			}
		}

		private async Task<string> ConvertTo16kHzAsync(string inputPath)
		{
			try
			{

				using var reader = new AudioFileReader(inputPath);
				
				if (reader.WaveFormat.SampleRate == 16000)
				{
					return inputPath;
				}

				var outputPath = Path.Combine(Path.GetTempPath(), $"whisper_temp_{Guid.NewGuid()}.wav");
				
				var resampler = new MediaFoundationResampler(reader, new WaveFormat(16000, 1));
				WaveFileWriter.CreateWaveFile(outputPath, resampler);
				
				return outputPath;
			}
			catch (Exception ex)
			{
				return inputPath;
			}
		}

		private WhisperFactory GetOrCreateFactory()
		{
			if (_cachedFactory == null)
			{
				lock (_lockObject)
				{
					if (_cachedFactory == null)
					{
						_cachedFactory = WhisperFactory.FromPath(_modelPath);
					}
				}
			}
			return _cachedFactory;
		}

		public void Dispose()
		{
			_cachedFactory?.Dispose();
		}
	}
}
