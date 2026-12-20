import { TableServiceClient, TableClient, UpdateMode } from "@azure/data-tables";
export declare class AzureTableSVC {
    tableServiceClient: TableServiceClient;
    constructor();
    CreateTableByName(tableName: any): Promise<void>;
    GetTableClient(tableName: any): TableClient;
    GetRecord(tableName: any, partitionKey: any, rowKey: any): Promise<any>;
    getDataByPartitionKey(partitionKey: string, tableName: any): Promise<any[]>;
    AddRecord(tableName: any, data: any): Promise<void>;
    UpdateRecord(tableName: any, data: any, mode?: UpdateMode): Promise<void>;
    GetRecordsByStrFilter(tableName: string, queryString: string): Promise<import("@azure/core-paging").PagedAsyncIterableIterator<import("@azure/data-tables").TableEntityResult<Record<string, unknown>>, import("@azure/data-tables").TableEntityResultPage<Record<string, unknown>>, import("@azure/core-paging").PageSettings>>;
    AddBulkData(tableName: any, tasks: any): Promise<void>;
    DeleteRecord(tableName: any, partitionKey: any, rowKey: any): Promise<void>;
    updateBulkData(tableName: any, tasks: any, mode?: UpdateMode): Promise<void>;
    splitArray(array: any, chunkSize: any): Promise<any[]>;
}
export interface ICommonColumn {
    partitionKey?: string;
    rowKey?: any;
    etag?: string;
}
interface IViewDetails {
    filter: Filter[];
    column: {
        field: string;
        as?: string;
    }[];
    primaryMatching?: string;
    foreignMatchingKey?: string;
    secondaryMatching?: string;
    foreignSecondaryMatchingKey?: string;
}
interface IViewTableDetails {
    details: IViewDetails;
    matchingKeyField: string;
    partitionKey: string;
    isPrimary?: boolean;
    rowKeyField?: string;
}
export interface IView {
    name: string;
    details: IViewTableDetails[];
    partitionKey?: string;
    rowKey?: string;
    otherColumn?: {
        primaryPartitionKey: string;
        foreignPartitionKey: string;
        primaryMatching: string;
        foreignMatchingKey: string;
        mapping: {
            primary: {
                field: string;
                type: ViewFieldType;
            };
            foreign: {
                field: string;
                type: ViewFieldType;
                as?: string;
            }[];
        };
        primaryFilter: Filter[];
        foreignFilter: Filter[];
        rowKeyField: string;
    }[];
    version?: string;
}
export declare enum ViewFieldType {
    arrayObject = "arrayObject",
    object = "object",
    string = "string"
}
export interface Filter {
    field: string;
    operator: "eq" | 'neq' | 'contains' | 'doesnotcontain' | 'startswith' | 'endswith' | 'isnull' | 'isnotnull' | 'isempty' | 'isnotempty' | 'isnotnullorempty' | 'isnullorempty' | 'gte' | 'lte' | 'lt' | 'gt';
    value: string[] | number[] | Boolean[];
    fieldType?: "TEXT" | "DateTimeOffset" | "char(10)" | "char(255)" | "varchar(8000)" | "Boolean";
    IsPrimaryKey?: boolean;
    IsDateTimeFilter?: boolean;
    logicalOperators?: 'And' | 'Or';
}
export {};
