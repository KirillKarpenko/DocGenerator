import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { NavbarComponent } from '../navbar/navbar.component';
import { TemplateService } from '../../services/template.service';

@Component({
  selector: 'app-template-form',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './template-form.component.html',
  styleUrls: ['./template-form.component.scss'],
})
export class TemplateFormComponent implements OnInit {
  isEdit = false;
  templateId: string | null = null;
  loading = false;
  saving = false;
  error = '';

  title = '';
  description = '';
  content = '';

  previewHtml: SafeHtml = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private templateService: TemplateService,
    private sanitizer: DomSanitizer
  ) {}

  ngOnInit(): void {
    this.templateId = this.route.snapshot.paramMap.get('id');
    this.isEdit = !!this.templateId;

    if (this.isEdit) {
      this.loading = true;
      this.templateService.getById(this.templateId!).subscribe({
        next: (t) => {
          this.title = t.title ?? '';
          this.description = t.description ?? '';
          this.content = t.content ?? '';
          this.updatePreview();
          this.loading = false;
        },
        error: () => { this.error = 'Failed to load template.'; this.loading = false; },
      });
    }
  }

  get fieldNames(): string[] {
    const matches = this.content.match(/<(\w+)>/g) ?? [];
    return [...new Set(matches.map(m => m.slice(1, -1)))];
  }

  updatePreview(): void {
    const html = this.content.replace(/<(\w+)>/g, '<u>$1</u>');
    this.previewHtml = this.sanitizer.bypassSecurityTrustHtml(html);
  }

  save(): void {
    if (!this.title.trim() || !this.content.trim()) {
      this.error = 'Title and content are required.';
      return;
    }

    this.saving = true;
    this.error = '';

    const fieldsJson = JSON.stringify(this.fieldNames);

    if (this.isEdit) {
      this.templateService.update(this.templateId!, {
        id: this.templateId!,
        title: this.title,
        description: this.description,
        content: this.content,
        fieldsJson,
      }).subscribe({
        next: () => this.router.navigate(['/templates']),
        error: () => { this.error = 'Failed to save.'; this.saving = false; },
      });
    } else {
      this.templateService.create({
        title: this.title,
        description: this.description,
        content: this.content,
        fieldsJson,
      }).subscribe({
        next: (t) => this.router.navigate(['/templates']),
        error: () => { this.error = 'Failed to create.'; this.saving = false; },
      });
    }
  }

  goBack(): void { this.router.navigate(['/templates']); }
}