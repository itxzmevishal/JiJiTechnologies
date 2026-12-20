import { GraphApi } from '../graph-api';
import { AppState } from '../appstate';
import { DBManager } from '..';
import { SQLDBManager } from '../database-manager';
import { MigratorService } from '../migrator-service';
import { RequestApi } from '../request-api';
export declare class SharepointService {
    private migGraphApi;
    private appState;
    actionMsg: string;
    dbManager: DBManager;
    SQLDBManager: SQLDBManager;
    migratorService: MigratorService;
    graphapi: GraphApi;
    requestApi: RequestApi;
    SourceTokenName: string;
    TargetTokenName: string;
    constructor(migGraphApi: GraphApi, appState: AppState);
    migrateSPSites(data: any): Promise<any>;
    reMigrateSPSites(reMigrationResult: any): Promise<any>;
    migrateSites(site_req: any, data: any): Promise<unknown>;
    getSiteMigrationStatus(data: any): Promise<any>;
    _sleep(ms: number): Promise<unknown>;
    private UpdateStatus;
    updateStatusAndResult(data: any): Promise<void>;
    deleteSPInstance(jobId: any): Promise<unknown>;
    updateDataInDB(tableName: any, values: any, action?: any): Promise<void>;
}
