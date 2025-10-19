using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Util.Store;
using UnityEditor;
using UnityEngine;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal static class GoogleSheetService
	{
		private static readonly string[] _scopes = new[]
		{
			SheetsService.Scope.Spreadsheets
		};
		
		public static SheetsService Service { get; private set; }

		private static string _tokenPath;

		[MenuItem("Tools/DTech/Google Sheets Configs/Auth")]
		public static void AuthGoogle()
		{
			GoogleSheetSettings settings = GoogleSheetSettings.Instance;
			if (settings == null)
			{
				Debug.LogError($"{nameof(GoogleSheetSettings)} is not found!");
				return;
			}

			string path = Application.dataPath.Replace("Assets", string.Empty);
			_tokenPath = Path.Combine(path, "googlesheets_token");
			if (!TryAuthorization(settings, out UserCredential credential))
			{
				return;
			}

			Service = new SheetsService(new BaseClientService.Initializer
			{
				HttpClientInitializer = credential,
				ApplicationName = settings.ApplicationName,
			});
		}
		
		public static SpreadsheetsResource.ValuesResource.GetRequest GetValuesRequest(string tableId, string range)
		{
			return Service.Spreadsheets.Values.Get(tableId, range);
		}

		private static bool TryAuthorization(GoogleSheetSettings settings, out UserCredential credential)
		{
			credential = default;
			string credentialsData = settings.Credentials;
			if (string.IsNullOrEmpty(credentialsData))
			{
				Debug.LogError("Google Sheet Credentials is null or empty!");
				return false;
			}

			ServicePointManager.ServerCertificateValidationCallback += CertificateValidationCallback;
			using var stream = GetStream(credentialsData);
			try
			{
				ClientSecrets secrets = GoogleClientSecrets.Load(stream).Secrets;
				FileDataStore dataStore = new FileDataStore(_tokenPath, true);
				credential = GoogleWebAuthorizationBroker.AuthorizeAsync(secrets, _scopes, settings.UserName,
						CancellationToken.None, dataStore)
					.Result;
			}
			catch (Exception exception)
			{
				Debug.LogError(exception.ToString());
				return false;
			}
			finally
			{
				Debug.Log($"Credential file saved to: {_tokenPath}");
			}

			return true;
		}

		private static Stream GetStream(string credentials)
		{
			var stream = new MemoryStream();
			var writer = new StreamWriter(stream);
			writer.Write(credentials);
			writer.Flush();
			stream.Position = 0;
			return stream;
		}
		
		private static bool CertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslpolicyerrors)
		{
			ServicePointManager.ServerCertificateValidationCallback -= CertificateValidationCallback;
			bool isOk = true;
			if (sslpolicyerrors != SslPolicyErrors.None)
			{
				for (int i = 0; i < chain.ChainStatus.Length; i++)
				{
					if (chain.ChainStatus[i].Status != X509ChainStatusFlags.RevocationStatusUnknown)
					{
						chain.ChainPolicy.RevocationFlag = X509RevocationFlag.EntireChain;
						chain.ChainPolicy.RevocationMode = X509RevocationMode.Online;
						chain.ChainPolicy.UrlRetrievalTimeout = new TimeSpan(0, 1, 0);
						chain.ChainPolicy.VerificationFlags = X509VerificationFlags.AllFlags;
						bool chainIsValid = chain.Build((X509Certificate2)certificate);
						if (!chainIsValid)
						{
							isOk = false;
						}
					}
				}
			}
            
			return isOk;
		}
	}
}