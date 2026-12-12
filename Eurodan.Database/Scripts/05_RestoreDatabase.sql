USE master;
DECLARE @data NVARCHAR(400) = CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(400));
DECLARE @log NVARCHAR(400) = CAST(SERVERPROPERTY('InstanceDefaultLogPath') AS NVARCHAR(400));
DECLARE @sql NVARCHAR(MAX) = N'
RESTORE DATABASE EurodanDB_Restore
FROM DISK = N''EurodanDB_Backup.bak''
WITH MOVE N''EurodanDB'' TO N''' + @data + N'EurodanDB_Restore.mdf'',
	 MOVE N''EurodanDB_log'' TO N''' + @log + N'EurodanDB_Restore.ldf'',
	 RECOVERY;';
EXEC sys.sp_executesql @sql;