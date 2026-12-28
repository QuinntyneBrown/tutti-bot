import { httpResource } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { type Profile } from '../../shared/profiles/profile';
import { type Settings } from './settings';

@Injectable({ providedIn: 'root' })
export class SettingsApi {
  settings() {
    return httpResource<Settings>(() => '/api/settings');
  }

  profiles() {
    return httpResource<Profile[]>(() => '/api/settings/profiles');
  }
}
