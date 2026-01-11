using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace MyMvcApp.Views
{
    public class idex : PageModel
    {
        private readonly ILogger<idex> _logger;

        public idex(ILogger<idex> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }
    }
}