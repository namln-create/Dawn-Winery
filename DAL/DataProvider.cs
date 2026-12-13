using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DawnWinery.DAL;

/// <summary>
/// Lớp trung gian làm việc với SQL Server qua ADO.NET.
/// MỌI câu lệnh đều truyền giá trị bằng SqlParameter (không cộng chuỗi)
/// để chống SQL Injection.
/// </summary>
public static class DataProvider
{
    public static string ConnectionString =>
        ConfigurationManager.ConnectionStrings["DawnWinery"]?.ConnectionString
        ?? throw new ConfigurationErrorsException("Thiếu chuỗi kết nối 'DawnWinery' trong App.config");

    public static SqlConnection OpenConnection()
    {
        var conn = new SqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    /// <summary>Tạo SqlCommand và gắn tham số. Dùng chung cho cả trường hợp có Transaction.</summary>
    public static SqlCommand CreateCommand(SqlConnection conn, string sql,
        SqlTransaction? tran = null, params SqlParameter[] parameters)
    {
        var cmd = new SqlCommand(sql, conn, tran);
        cmd.Parameters.AddRange(parameters);
        return cmd;
    }

    public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = CreateCommand(conn, sql, null, parameters);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = CreateCommand(conn, sql, null, parameters);
        return cmd.ExecuteNonQuery();
    }

    public static object? ExecuteScalar(string sql, params SqlParameter[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = CreateCommand(conn, sql, null, parameters);
        var result = cmd.ExecuteScalar();
        return result == DBNull.Value ? null : result;
    }

    /// <summary>
    /// Chạy một nhóm câu lệnh trong MỘT SqlTransaction: thành công thì Commit,
    /// có lỗi ở bất kỳ bước nào thì Rollback toàn bộ và ném TransactionRollbackException.
    /// </summary>
    public static T ChayTrongTransaction<T>(Func<SqlConnection, SqlTransaction, T> work)
    {
        using var conn = OpenConnection();
        using var tran = conn.BeginTransaction();
        try
        {
            T kq = work(conn, tran);
            tran.Commit();
            return kq;
        }
        catch (Exception ex)
        {
            tran.Rollback();
            throw new TransactionRollbackException(ex.Message, ex);
        }
    }

    /// <summary>Tạo tham số có kiểu rõ ràng.</summary>
    public static SqlParameter P(string name, SqlDbType type, object? value, int size = 0)
    {
        var p = size > 0 ? new SqlParameter(name, type, size) : new SqlParameter(name, type);
        p.Value = value ?? DBNull.Value;
        return p;
    }
}

/// <summary>Lỗi phát sinh bên trong một Transaction – mọi thay đổi đã được Rollback.</summary>
public class TransactionRollbackException : Exception
{
    public TransactionRollbackException(string message, Exception? inner = null) : base(message, inner) { }
}
