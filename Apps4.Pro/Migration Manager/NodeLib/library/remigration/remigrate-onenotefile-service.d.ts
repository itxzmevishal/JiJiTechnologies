import { GraphApi } from "../graph-api";
import { AppState } from "..";
import { MigratorService } from "../migrator-service";
import { MigrateOneNote } from "../migration/migrate-onenote.service";
import { MigrateUserOneNoteFile } from "../migration/migrate-onenotefile.service";
import { RequestApi } from "../request-api";
export declare class RemigrateUserOneNoteFile {
    private graphApi;
    private appState;
    migrateDriveOneNoteFile: MigrateUserOneNoteFile;
    private SourceTokenName;
    private TargetTokenName;
    private SourceOneNoteTokenName;
    private TargetOneNoteTokenName;
    private ChannelsInfo;
    oneNoteService: MigrateOneNote;
    migrationService: MigratorService;
    reMigrationResult: any;
    requestApi: RequestApi;
    constructor(graphApi: GraphApi, appState: AppState);
    reStartDriveOneNoteFiles(migrationResult: any): Promise<void>;
    private isModified;
    updateStatus(progressMsg: any, results: any): Promise<void>;
    rerunDriveOneNoteFile(os: any, reMigrationResult: any): Promise<void>;
    rerunDriveOneNoteFileSection(actionRst: any, srcsec: any, newnotebook: any, sourceNoteData: any, result: any, secMsg: any): Promise<void>;
    rerunDriveOneNoteFilePage(actionRst: any, section: any, oRstSec: any, sourceNoteData: any, newnotebook: any, secMsg: any): Promise<void>;
    retryDriveOneNoteFile(OnedriveSetting: any, migrationresult: any): Promise<void>;
}
