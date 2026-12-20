import { AppState } from '../../';
import { YammerApi } from '../yammer-api';
import { GraphTokenService } from '../../graph-token';
import { TMSettings } from '../../tm.settings';
import { SQLDBManager } from '../../database-manager';
import { GraphApi } from '../../graph-api';
export declare class ExportYammerTopics {
    private yammerApiService;
    private graphTokenService;
    private appState;
    SourceTokenName: string;
    TargetTokenName: string;
    tmSettings: TMSettings;
    sqlDBManager: SQLDBManager;
    GraphApi: GraphApi;
    yammerCommon: any;
    constructor(yammerApiService: YammerApi, graphTokenService: GraphTokenService, appState: AppState);
    readandPostTopics(networkInfo: any, startDate: any, enddate: any, migrationResult: any, actionMsg: any): Promise<void>;
    getandPostTopics(networkInfo: any, topic: any, startDate: any, enddate: any, migrationResult: any, actionMsg: any): Promise<void>;
}
