import { AppState } from '../../appstate';
import { SQLDBManager } from '../../database-manager';
import { GraphApi } from '../../graph-api';
import { TMSettings } from '../../tm.settings';
export declare class MigrateEducationTeam {
    private migrationGraphApi;
    private appState;
    tmSettings: TMSettings;
    SQLDbmanager: SQLDBManager;
    SourceAssignTokenName: string;
    TargetAssignTokenName: string;
    SourceGraphToken: string;
    TargetGraphToken: string;
    SourceTokenName: string;
    TargetTokenName: string;
    constructor(migrationGraphApi: GraphApi, appState: AppState);
    migrateClassgrade(ts: any, action: any): Promise<void>;
}
