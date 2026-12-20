import { SQLDBManager } from '../../database-manager';
import { GraphTokenService } from '../../graph-token';
import { TMSettings } from '../../tm.settings';
import { YammerApi } from '../yammer-api';
import { AppState } from '../../appstate';
import { YammerCommon } from '../yammer-common';
import { GraphApi } from '../../graph-api';
import { VivaGRaphApi } from '../viva-graphApi';
export declare class ImportYammerFiles {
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
    yammerCommon: YammerCommon;
    graphApi: GraphApi;
    ymrJobPath: any;
    vivaengageService: VivaGRaphApi;
    constructor(yammerApiService: YammerApi, graphTokenService: GraphTokenService, appState: AppState);
    down_uplFile(networkInfo: any, srcgrp: any, trgtResult: any, migrationResult: any, srcgrpFiles: any, msg: any): Promise<void>;
}
