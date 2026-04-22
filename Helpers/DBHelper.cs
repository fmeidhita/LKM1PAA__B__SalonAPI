namespace SalonAPI.Helpers
{
    public class DBHelper
    {
        public static object Success(object data)
        {
            return new
            {
                status = "success",
                data = data
            };
        }

        public static object Error(string message)
        {
            return new
            {
                status = "error",
                message = message
            };
        }
    }
}