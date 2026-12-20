import { SQLDBManager } from "../../database-manager";
import { GraphApi } from "../../graph-api";
import { AppState } from '../../appstate';
export declare class YammerVivaFile {
    private migGraphApi;
    private appState;
    SQLDBManager: SQLDBManager;
    SourceTokenName: string;
    TargetTokenName: string;
    SourceYammerTokenName: string;
    TargetYammerTokenName: string;
    count: number;
    t_count: number;
    yammerCommon: any;
    actionMsg: string;
    constructor(migGraphApi: GraphApi, appState: AppState);
    migrateFilesTab(groupSettings: any, networkInfo: any, prgMsg: any): Promise<void>;
    migrateFiles1(sourceGroupDetails: any, srcFolderId: any, folderPath: any, trgtFolderId: any, sDriveId: any, tDriveId: any, result: any, targetGroupDetails: any, groupSettings: any): Promise<void>;
    resolveMigratedFiled(sourceOfficeGroupId: any, filePath: any, file: any, msg: any, s_driveId?: any, t_driveId?: any, action?: any, targetOfficeGroupId?: any, groupSettings?: any): Promise<{}>;
    download_uploadFile1(sourceOfficeGroupId: any, filePath: any, file: any, msg: any, s_driveId?: any, t_driveId?: any, action?: any, targetOfficeGroupId?: any, groupSettings?: any): Promise<void>;
    uploadLargeFile1(buffer: any, file: any, filePath: any, uploadUrl: any, msg: any): Promise<any>;
    uploadSmallFile1(buffer: any, file: any, uploadUrl: any, msg: any): Promise<any>;
    deletelocalFile(filePath: any): Promise<void>;
    private _sleep;
    migrateExternalFiles(networkInfo: any, group: any, migrationResult: any, prgMsg: any, actionResult: any, Pagging?: any): Promise<void>;
}
