import { AppState } from '../../';
import { YammerApi } from '../yammer-api';
import { GraphTokenService } from '../../graph-token';
import { TMSettings } from '../../tm.settings';
import { SQLDBManager } from '../../database-manager';
import { GraphApi } from '../../graph-api';
import { YammerCommon } from '../yammer-common';
import { VivaGRaphApi } from '../viva-graphApi';
export declare class MigrateYammerFiles {
    private yammerApiService;
    private graphTokenService;
    private appState;
    endDate: string;
    startDate: string;
    retryCount: number;
    SourceTokenName: string;
    TargetTokenName: string;
    tmSettings: TMSettings;
    sqlDBManager: SQLDBManager;
    ymrJobPath: any;
    GraphApi: GraphApi;
    yammerCommon: YammerCommon;
    vivaengageService: VivaGRaphApi;
    constructor(yammerApiService: YammerApi, graphTokenService: GraphTokenService, appState: AppState);
    down_uplFile(networkInfo: any, srcgrp: any, trgtResult: any, migrationResult: any, srcgrpFiles: any, msg: any): Promise<void>;
    readFileAsBuffer(file: any): Promise<Buffer<any>>;
    s2ab(s: any): Promise<ArrayBuffer>;
    arrayBufferToBufferCycle(ab: any): Promise<Buffer<any>>;
    downloadFile(networkInfo: any, srcgrp: any, trgtResult: any, migrationResult: any, srcgrpFiles: any, msg: any): Promise<{
        alreadyMigrate: boolean;
        file?: undefined;
        srcgrpFiles?: undefined;
        fresult?: undefined;
        alreadyMigrated?: undefined;
    } | {
        file: any;
        srcgrpFiles: any;
        fresult: any;
        alreadyMigrate?: undefined;
        alreadyMigrated?: undefined;
    } | {
        alreadyMigrated: boolean;
        alreadyMigrate?: undefined;
        file?: undefined;
        srcgrpFiles?: undefined;
        fresult?: undefined;
    }>;
    uploadFile(networkInfo: any, srcgrp: any, trgtResult: any, migrationResult: any, file: any, srcgrpFiles: any, fileResult: any, msg: any, fileSizeData?: any): Promise<void>;
    upload_DummyFile(network_id: any, srcgrp: any, msg: any): Promise<void>;
    getSourceOfficeGroupId(groupSettings: any): Promise<any>;
    getOfficeGroupId(groupName: string, action: 'source' | 'target'): Promise<any>;
}
