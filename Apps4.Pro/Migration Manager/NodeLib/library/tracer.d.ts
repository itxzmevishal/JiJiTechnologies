import { SQdatabase } from './sqlite.service';
import { DBManager } from './db-manager';
export declare class Tracer {
    private static Service;
    private static LogLevel;
    static sqdata: SQdatabase;
    static consoleLogs: any[];
    static Initialize(db: DBManager, service: any): Promise<void>;
    static SetLogLevel(level: any): void;
    static GetLogLevel(): string;
    static LogError(e: any, msg?: string): Promise<unknown>;
    static LogInfo(msg: string, obj?: any): Promise<unknown>;
    static LogCriticalInfo(msg: any, obj?: any): Promise<unknown>;
    static ConsoleLog(msg: string, obj?: any): void;
    static GetConsoleLogs(): any[];
    static GetStorageQuotaLogs(): Promise<unknown>;
    static GetRecords(): Promise<any[]>;
    static getJobLogs(data: any): Promise<string>;
    static GetLoggerLogs(data: any, ProfileId?: any): Promise<unknown>;
    static GetErrorMsg(errorobj: any): Promise<string>;
    static StringifyObj(obj: any): string;
}
