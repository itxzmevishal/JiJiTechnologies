import { AppState } from '../..';
import { YammerApi } from '../yammer-api';
import { GraphTokenService } from '../../graph-token';
import { TMSettings } from '../../tm.settings';
import { SQLDBManager } from '../../database-manager';
import { ExportYammer } from './export-yammer';
import { GraphApi } from '../../graph-api';
export declare class ExportYammerFiles {
    private yammerApiService;
    private graphTokenService;
    private appState;
    tmSettings: TMSettings;
    sqlDBManager: SQLDBManager;
    exportYammer: ExportYammer;
    SourceTokenName: string;
    TargetTokenName: string;
    GraphApi: GraphApi;
    yammerCommon: any;
    reMigrationResult: any;
    constructor(yammerApiService: YammerApi, graphTokenService: GraphTokenService, appState: AppState);
    down_uploadFile(networkInfo: any, srcgrp: any, migrationResult: any, srcgrpFiles: any, msg: any): Promise<void>;
    readFileAsBuffer(file: any): Promise<Buffer<any>>;
    s2ab(s: any): Promise<ArrayBuffer>;
    arrayBufferToBufferCycle(ab: any): Promise<Buffer<any>>;
}
