using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Data;

namespace DapperLibrary.DbContexts;

internal partial class Operations: IDapperOperations
{
    private readonly DapperContext dapperContext;

    public Operations(DapperContext dapperContext)
    {
        this.dapperContext = dapperContext;
    }

}