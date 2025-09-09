using Serenity;
using Serenity.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace MovieTutorial.MovieDB;

public partial class PersonGridAttribute : CustomEditorAttribute
{
    public const string Key = "MovieTutorial.MovieDB.PersonGrid";

    public PersonGridAttribute()
        : base(Key)
    {
    }
}