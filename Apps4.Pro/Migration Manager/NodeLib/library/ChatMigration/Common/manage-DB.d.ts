export declare class ManageDataBase {
    static openDBConnection(PC_dbName?: any): Promise<any>;
    static getSettingsFromDB(tableName: any, columns: any, keys: string[], values: string[], isReturn1stVal?: boolean, dbName?: any): Promise<any>;
    static getDetailsColumnFromDB(tableName: any, keys: string[], values: string[], isReturn1stVal?: boolean, isNotEQStatusCode?: boolean, dbName?: any): Promise<any>;
    static getRecordDetailsByStatusCodeNot0(tableName: any, columns: string[], IndexColumns: string[], IndexVals: string[], dbName?: any): Promise<any[]>;
    static getRecordsDetailsByColumns(tableName: any, columns: string[], IndexColumns: string[], IndexVals: string[], dbName?: any): Promise<any[]>;
    static getRecordDetailsByJsonField(tableName: any, IndexColumns: string[], IndexVals: string[], jsonField: string, jsonValue: string, dbName?: any): Promise<any>;
    static getRecordsDetailsWithFailedMessageUrls(tableName: any, IndexColumns: string[], IndexVals: string[], dbName?: any): Promise<any[]>;
    static getRecordsFromDB(tableName: any, columns: any, keys: string[], values: string[], isReturn1stVal?: boolean, dbName?: any): Promise<any>;
    static getRecordsByIndexColumns(tableName: any, columns: string[], IndexColumns: string[], IndexVals: string[], dbName?: any): Promise<any[]>;
    static createTableIfNotExceed(dbName: any, tableName: string, columns: string[]): Promise<unknown>;
    static alterTableColumn(err: any, tableName: any, columns: any, values: any, dbName: any): Promise<void>;
    static executeQuery(tquery: any, dbName?: any): Promise<unknown>;
    static addRecordsUsingTransaction(tableName: any, columns: any, values: any, jobType?: any, dbName?: any): Promise<unknown>;
    static updateRecordsUsingTransaction(tableName: any, columns: any, IndexColumns: any, values: any, jobType?: any, dbName?: any): Promise<unknown>;
    static getRecordsQueryWithValue(tableName: any, IndexColStr: any, Columns: any, dbName?: any): Promise<any[]>;
    static getRecordsWithStrQuery(tableName: any, query: any, dbName?: any): Promise<any>;
    static checkifTableExists(tableName: any, dbName?: any): Promise<any[]>;
    static updateRecordWithColumns(tableName: any, columns: string[], IndexColumns: any, value: any, dbName?: any, jobType?: any): Promise<any[]>;
    static UpdatePrimaryKeyToOldTables(tableName: any, columns: any, primaryKeys: any, dbName: any): Promise<unknown>;
    static GetChatInfoFromDB(tableName: any, dbPath: any): void;
}
