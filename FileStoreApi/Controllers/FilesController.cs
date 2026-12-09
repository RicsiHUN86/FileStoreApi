using FileStoreApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FileStoreApi.Controllers
{
    [Route("files")]
    [ApiController]
    public class FilesController : Controller
    {
        private readonly IFileStore _fileStore;
        public FilesController(IFileStore fileStore)
        {
            _fileStore = fileStore;
        }
    }
}
