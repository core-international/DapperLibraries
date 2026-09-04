using System.ComponentModel;
using DapperLibrary.Data;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.DbContexts.Enumerable;
using DapperLibrary.DbContexts.Initialization;
using DapperLibrary.DbContexts.LowLevel;
using DapperLibrary.DbContexts.Schemas;
using DapperLibrary.DbContexts.WithDynamicParameters;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    internal ILowLevelDapperContext LowLevel
    {
        get
        {
            field ??= new LowLevelDapperContext(this);
            return field;
        }
    }

    internal DapperSchema DapperSchema
    {
        get
        {
            field ??= new DapperSchema(this);
            return field;
        }
        set;
    }

    internal EnumerableContext EnumerableContext
    {
        get
        {
            field ??= new EnumerableContext(this);
            return field;
        }
    } = null!;

    public IParameterUtility ParameterUtility
    {
        get
        {
            field ??= new ParameterUtilityInternal(this);
            return field;
        }
        internal set;
    }

    internal Behavior Behavior
    {
        get
        {
            field ??= new Behavior();
            return field;
        }
        set;
    }

    internal IDataAdapterInitializer DataAdapterInitializer
    {
        get
        {
            if (field == null)
            {
                field = new DataAdapterInitializer();
                field.GetInsertCommand +=
                    (_, e) => { InsertCommandAvailable?.Invoke(this, e); };
                field.GetUpdateCommand +=
                    (_, e) => { UpdateCommandAvailable?.Invoke(this, e); };
                field.GetDeleteCommand +=
                    (_, e) => { DeleteCommandAvailable?.Invoke(this, e); };
            }

            return field;
        }
    }

    internal ConnectionOperations ConnectionOperations
    {
        get
        {
            field ??= new ConnectionOperations(this);
            return field;
        }
    }

    internal WithConnection WithConnection
    {
        get
        {
            field ??= new WithConnection(this);
            return field;
        }
    }

    internal WithDynamicParametersAndConnection WithDynamicParametersAndConnection
    {
        get
        {
            field ??= new WithDynamicParametersAndConnection(this);
            return field;
        }
    }

    internal WithDynamicParameters.WithDynamicParameters WithDynamicParameters
    {
        get
        {
            field ??= new WithDynamicParameters.WithDynamicParameters(this);
            return field;
        }
    }

    internal void OnBeforeSaveTable(CancelEventArgs e)
    {
        BeforeSaveTable?.Invoke(this, e);
    }
}