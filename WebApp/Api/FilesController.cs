

using Microsoft.AspNetCore.Mvc;
using Octokit;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace WebApp.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly GitHubClient _gitHubClient;
        private readonly string _githubToken;
        private readonly string _repositoryOwner;
        private readonly string _repositoryName;
        private readonly string _projectPath;

        public FilesController(IConfiguration configuration)
        {
            _githubToken = configuration["GitHubToken"];
            _repositoryOwner = configuration["RepositoryOwner"];
            _repositoryName = configuration["RepositoryName"];
            _projectPath = configuration["ProjectPath"];

            var tokenAuth = new Credentials(_githubToken);
            _gitHubClient = new GitHubClient(new ProductHeaderValue("MyApp"));
            _gitHubClient.Credentials = tokenAuth;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<string>>> GetFiles()
        {
            try
            {
                var repository = await _gitHubClient.Repository.Get(_repositoryOwner, _repositoryName);
                if (repository == null)
                {
                    return NotFound("Repository not found");
                }

                var contents = await _gitHubClient.Repository.Content.GetAllContents(repository.Id, _projectPath);
                if (contents == null)
                {
                    return NotFound("Project path not found");
                }

                var files = contents.Select(c => c.Name).ToList();

                return Json(files);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}