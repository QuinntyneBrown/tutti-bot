import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Button, ErrorPage } from '@tutti/components';

@Component({
  selector: 'app-not-found-page',
  templateUrl: './not-found-page.html',
  styleUrl: './not-found-page.scss',
  imports: [Button, ErrorPage, RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NotFoundPage {}
