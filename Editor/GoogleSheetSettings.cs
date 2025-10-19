using UnityEditor;
using UnityEngine;

namespace DTech.GoogleSheetsConfigs.Editor
{
	[CreateAssetMenu(menuName = "DTech/Google Sheets Configs/Sheet Settings", fileName = nameof(GoogleSheetSettings))]
	internal sealed class GoogleSheetSettings : ScriptableObject
	{

		[SerializeField, Tooltip("Application name for Google Sheets API")]
		private string _applicationName;

		[SerializeField]
		private string _userName;
		
		[SerializeField]
		private string _clientId;

		[SerializeField]
		private string _projectId;
		
		[SerializeField]
		private string _clientSecret;
		
		public string ApplicationName => _applicationName;

		public string UserName => _userName;
		
		public string Credentials => string.IsNullOrEmpty(_clientId) || string.IsNullOrEmpty(_projectId) || string.IsNullOrEmpty(_clientSecret)
			? string.Empty
			: "{\"installed\":{\"client_id\":\"" + _clientId + "\"," +
			"\"project_id\":\"" + _projectId + "\"," +
			"\"auth_uri\":\"https://accounts.google.com/o/oauth2/auth\"," +
			"\"token_uri\":\"https://oauth2.googleapis.com/token\"," +
			"\"auth_provider_x509_cert_url\":\"https://www.googleapis.com/oauth2/v1/certs\"," +
			"\"client_secret\":\"" + _clientSecret + "\"," +
			"\"redirect_uris\":[\"urn:ietf:wg:oauth:2.0:oob\"," +
			"\"http://localhost\"]}}";

		internal static GoogleSheetSettings Instance
		{
			get
			{
				if (_instance == null)
				{
					string[] guids = AssetDatabase.FindAssets($"t:ScriptableObject");
					foreach (string guid in guids)
					{
						string path = AssetDatabase.GUIDToAssetPath(guid);
						var scriptableObject = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
						if (scriptableObject is GoogleSheetSettings settings)
						{
							_instance = settings;
							break;
						}
					}
				}
				
				return _instance;
			}
		}
		
		private static GoogleSheetSettings _instance;
	}
}