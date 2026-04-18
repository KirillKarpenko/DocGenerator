import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { NavbarComponent } from '../navbar/navbar.component';
import { TemplateService } from '../../services/template.service';
import { TemplateDto } from '../../models/models';

@Component({
  selector: 'app-templates',
  standalone: true,
  imports: [CommonModule, NavbarComponent],
  templateUrl: './templates.component.html',
  styleUrls: ['./templates.component.scss'],
})
export class TemplatesComponent implements OnInit {
  templates: TemplateDto[] = [];
  loading = true;
  error = '';

  constructor(private templateService: TemplateService, private router: Router) {}

  ngOnInit(): void {
    this.templateService.getAll().subscribe({
      next: (data) => { this.templates = data; this.loading = false; },
      error: () => { this.error = 'Failed to load templates.'; this.loading = false; },
    });
  }

  useTemplate(id: string): void {
    this.router.navigate(['/templates', id]);
  }
}
