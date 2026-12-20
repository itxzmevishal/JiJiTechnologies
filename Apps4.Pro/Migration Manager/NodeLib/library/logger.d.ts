export declare class Logger {
    static LogPrefix: string;
    private static currentLogLevel;
    static setLogLevel(level: any): void;
    static resolveLogFilePath(logFilePath: any): any;
    static setLogFilePath(): void;
    static setJobLogLevel(level: any, jobId?: any, jobType?: any): void;
    static LogInfo(msg: any, detail?: any): void;
    static LogError(msg: any, error?: any): void;
}
