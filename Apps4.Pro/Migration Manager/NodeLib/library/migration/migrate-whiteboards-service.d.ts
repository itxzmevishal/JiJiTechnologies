import { GraphApi } from '../graph-api';
import { AppState } from '../appstate';
import { TMSettings } from '../tm.settings';
export declare class MigrateWhiteBoard {
    private migrationGraphApi;
    private appState;
    filesResult: any[];
    count: number;
    t_count: number;
    actionMsg: string;
    jobCreateTime: any;
    SourceOneDriveToken: string;
    TargetOneDriveToken: string;
    tmSettings: TMSettings;
    constructor(migrationGraphApi: GraphApi, appState: AppState);
    MigrateWhiteboard(ods: any, migrationResult: any, actionMsg?: any): Promise<any>;
    MigrateWhiteboardfile(ods: any, migrationResult: any, input?: any, actionMsg?: any): Promise<void>;
    down_uplFile(ods: any, srcFile: any, fmsg: any, filePath: any, migrationResult: any): Promise<void>;
    addPermission(ods: any, srcfile: any, uploObj: any, migrationResult: any, fmsg: any): Promise<void>;
    addFilePermission(ods: any, uploObj: any, perm: any, trgtPerm: any, value: any, migrationResult: any): Promise<void>;
    uploadOneDriveFile(trgtMail: any, filePath: any, blob_data: any, fmsg?: any): Promise<any>;
    uploadOneDriveSmallFile(uploadSession: any, filePath: any, blob_data: any, fmsg: any): Promise<any>;
    uploadOneDriveLargeFile(uploadSession: any, filePath: any, blob_data: any, fmsg: any): Promise<any>;
    deletelocalFile(filePath: any): Promise<void>;
    updateResultinDB(jobType: any, tableName: any, result: any, action: any): Promise<void>;
    private isFileModified;
}
