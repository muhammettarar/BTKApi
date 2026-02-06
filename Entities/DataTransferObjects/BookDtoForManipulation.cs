using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DataTransferObjects
{
    public abstract record BookDtoForManipulation
    {
        [Required(ErrorMessage ="{PropertyName} Title is a required field")]
        [MinLength(2,ErrorMessage ="En az 2 karakter")]
        public string Title { get; init; }
        [Required]
        [Range(10,1000)]
        public decimal Price { get; init; }
    }
}