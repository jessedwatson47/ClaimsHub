using server.Entities;
using server.Result;

namespace server.Interfaces;

public interface IEobDocumentService
{
    Task<byte[]?> GenerateEobPdfAsync(int id);
}