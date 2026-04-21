import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { NavbarComponent } from '../navbar/navbar.component';
import { TemplateService } from '../../services/template.service';
import { DocumentService } from '../../services/document.service';
import { AuthService } from '../../services/auth.service';
import { TemplateDto, Role } from '../../models/models';

@Component({
  selector: 'app-template-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './template-detail.component.html',
  styleUrls: ['./template-detail.component.scss'],
})
export class TemplateDetailComponent implements OnInit {
  template: TemplateDto | null = null;
  fieldNames: string[] = [];
  fieldValues: Record<string, string> = {};
  docName = '';
  loading = true;
  saving = false;
  deleting = false;
  error = '';
  previewHtml: SafeHtml = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private templateService: TemplateService,
    private documentService: DocumentService,
    private auth: AuthService,
    private sanitizer: DomSanitizer
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.templateService.getById(id).subscribe({
      next: (t) => {
        this.template = t;
        this.fieldNames = this.extractFields(t.content);
        this.fieldNames.forEach(name => (this.fieldValues[name] = ''));
        this.updatePreview();
        this.loading = false;
      },
      error: () => { this.error = 'Failed to load template.'; this.loading = false; },
    });
  }

  get isAdmin(): boolean {
    return this.auth.currentUser$.value?.role === Role.Admin;
  }

  extractFields(content?: string | null): string[] {
    if (!content) return [];
    const matches = content.match(/<(\w+)>/g) ?? [];
    return [...new Set(matches.map(m => m.slice(1, -1)))];
  }

  updatePreview(): void {
    let html = this.template?.content ?? '';
    this.fieldNames.forEach(name => {
      const val = this.fieldValues[name] || `<u>${name}</u>`;
      html = html.replace(new RegExp(`<${name}>`, 'g'), `<u>${val}</u>`);
    });
    this.previewHtml = this.sanitizer.bypassSecurityTrustHtml(html);
  }

  save(): void {
    if (!this.template) return;
    const user = this.auth.currentUser$.value;
    if (!user) return;
    this.saving = true;
    this.documentService.create({
      userId: user.id,
      templateId: this.template.id,
      dataJson: JSON.stringify(this.fieldValues),
      name: this.docName || this.template.title || 'Document',
    }).subscribe({
      next: (doc) => this.router.navigate(['/my-templates']),
      error: () => { this.error = 'Failed to save document.'; this.saving = false; },
    });
  }

  editTemplate(): void {
    this.router.navigate(['/admin/templates', this.template!.id, 'edit']);
  }

  deleteTemplate(): void {
    if (!this.template || !confirm('Delete this template? All documents using it may be affected.')) return;
    this.deleting = true;
    this.templateService.delete(this.template.id).subscribe({
      next: () => this.router.navigate(['/templates']),
      error: () => { this.error = 'Failed to delete template.'; this.deleting = false; },
    });
  }

  goBack(): void { this.router.navigate(['/templates']); }
}