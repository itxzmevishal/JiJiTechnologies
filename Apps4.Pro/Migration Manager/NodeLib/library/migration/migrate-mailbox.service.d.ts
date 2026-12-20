import { GraphApi } from '../graph-api';
import { AppState } from '../appstate';
import { DBManager, SQdatabase } from '..';
import { TMSettings } from '../tm.settings';
import { SQLDBManager } from '../database-manager';
export declare class MailBoxService {
    private migGraphApi;
    private appState;
    actionMsg: string;
    dbManager: DBManager;
    SQLDBManager: SQLDBManager;
    tmSettings: TMSettings;
    sqldata: SQdatabase;
    SourceTokenName: string;
    TargetTokenName: string;
    constructor(migGraphApi: GraphApi, appState: AppState);
    migrateGroupMailBox(gs: any, actionMsg: any): Promise<void>;
    reMigrateMailBox(actionResult: any, actionMsg: any, action: any, failedResults?: any): Promise<void>;
    migrateMails(mail_req: any, JobId: any): Promise<unknown>;
    getMailMigrationStatus(JobId: any): Promise<any>;
    deleteMailProcess(jobId: any): Promise<void>;
    _sleep(ms: number): Promise<unknown>;
    private UpdateStatus;
}
