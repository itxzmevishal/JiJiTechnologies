import { GraphApi } from "../graph-api";
import { AppState } from "../appstate";
import { MigratorService } from "../migrator-service";
import { RequestApi } from "../request-api";
import { MigrateCommonUtil } from "../migration/migrate-common";
import { SQLDBManager } from "../database-manager";
import { SQdatabase } from "../sqlite.service";
export declare class ReMigrateStream {
    private migrationGraphApi;
    private appState;
    private requestapi;
    private SourceTokenName;
    private TargetTokenName;
    reMigrationResult: any;
    actionMsg: string;
    migrationService: MigratorService;
    mCommonUtil: MigrateCommonUtil;
    SQLDBManager: SQLDBManager;
    sql: SQdatabase;
    constructor(migrationGraphApi: GraphApi, appState: AppState, requestapi: RequestApi);
    reTryStream(jobSetting: any): Promise<void>;
    reStartStream(): Promise<void>;
    updateStatus(progressMsg: any, results: any): Promise<void>;
}
