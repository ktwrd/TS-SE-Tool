using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TSSE.Data.Model;

public class DependencyModel
{
    [MaxLength(1000)]
    public string Value { get; set; } = string.Empty;
}
