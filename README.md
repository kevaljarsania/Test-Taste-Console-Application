## API Configuration

This application uses the [Solar System OpenData API](https://api.le-systeme-solaire.net/en/), which requires an API key for authentication.

### Setting up the API Key

The application uses **.NET User Secrets** to securely store the API key during local development. The API key is not hardcoded in the source code or committed to the repository.

Follow these steps to configure your API key:

1. Generate a free API key from the [Solar System API Key page](https://api.le-systeme-solaire.net/generatekey.html).
2. Open the solution in Visual Studio.
3. Right-click the console project in Solution Explorer and select **Manage User Secrets**.
4. Add the following configuration to `secrets.json`:

```json
{
  "SolarSystem": {
    "ApiKey": "YOUR_API_KEY"
  }
}
```

5. Save the file.

Alternatively, you can configure the secret using the .NET CLI from the project directory:

```bash
dotnet user-secrets set "SolarSystem:ApiKey" "YOUR_API_KEY"
```

The application reads the API key from configuration at runtime and uses it as a Bearer Token in the HTTP Authorization header.

**Note:** User Secrets are stored outside the project directory and are not included in the Git repository. Each developer or reviewer must configure their own API key before running the application.