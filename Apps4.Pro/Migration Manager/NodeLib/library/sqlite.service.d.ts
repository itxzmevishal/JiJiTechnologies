export declare class SQdatabase {
    migResult: any;
    constructor();
    allQuery(query: string, params?: any[]): Promise<unknown>;
    runQuery(query: string, params?: any[]): Promise<unknown>;
    getQuery(query: any): Promise<unknown>;
    openDBConnection(PC_dbName?: any): Promise<any>;
    createTableIfNotExceed(dbName: any, tableName: string, primaryKey: string, primaryKeyType?: string): Promise<unknown>;
    addRecords(tableName: any, primaryKey: any, primaryKeyText: any, records: any[], dbName?: any): Promise<any>;
    getRecords(tableName: any): Promise<any[]>;
    getRecordsWithColumn(tableName: any, columns?: string[]): Promise<any[]>;
    getRecordsByIndex(tableName: any, IndexColumn: any, IndexVal: any, dbName?: any): Promise<any[]>;
    updateRecords(tableName: any, IndexColumn: any, IndexVal: any, data: any, dbName?: any): Promise<unknown>;
    removeRecord(tableName: any, key: any, value: any, dbname?: any): Promise<void>;
    openDBConnectionwithDB(DBName: any): Promise<any>;
    getRecordsWithColumns(tableName: any, IndexColumn: any, IndexVal: any, Columns: any, dbName?: any): Promise<any[]>;
    setRecordsWithColumns(tableName: any, columns: any, values: any, dbName?: any): Promise<any[]>;
    updateRecordsWithColumns(tableName: any, columns: any, values: any, IndexColumn: any, indexValue: any, dbName?: any): Promise<any[]>;
    deleteTableData(tableName: any, dbName?: any): Promise<unknown>;
    checkifTableExists(tableName: any, dbName?: any): Promise<any[]>;
}
