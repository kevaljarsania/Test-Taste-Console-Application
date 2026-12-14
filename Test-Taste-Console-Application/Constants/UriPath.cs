namespace Test_Taste_Console_Application.Constants
{
    public static class UriPath
    {
        public const string BaseUri = "https://api.le-systeme-solaire.net";
        private const string BodiesUri = "/rest/bodies";

        public const string GetAllPlanetsWithMoonsQueryParameters =
            BodiesUri + "?data=id,semiMajorAxis,moons,moon,rel&filter[]=isPlanet,neq,false";

        public const int MoonDetailsPageSize = 100;

        public static string GetAllMoonsWithDetailsQueryParameters(int pageNumber)
        {
            return BodiesUri +
                   "?data=id,mass,massValue,massExponent,avgTemp,gravity,bodyType" +
                   "&filter[]=bodyType,eq,Moon&order=id,asc&page=" +
                   pageNumber + "," + MoonDetailsPageSize;
        }
    }
}
