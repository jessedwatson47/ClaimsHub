namespace server.Result;
public class Result<T>
{
    public enum ResultTypes
    {
        Success,
        Fail,
        Error
    }
    public T Data {get; set;} = default(T);
    public ResultTypes Status {get; set;}
    public string ErrorMessage {get; set;} = string.Empty;
    public Result(T data, ResultTypes status, string errorMessage)
    {
        Data = data;
        Status = status;
        ErrorMessage = errorMessage;
    }
}