

# SshDeploy

A lightweight, framework-agnostic CLI for deploying local directories to remote servers over SSH.

## Why SshDeploy?

Deploying web applications to remote hosting environments isn't always as straightforward as clicking **Publish** in an IDE.

For example, when deploying to a Windows VPS running IIS, a usable Visual Studio Web Deploy publish profile may not be available. Developers may have to publish their applications locally, then manually transfer the generated files to the server using tools such as FileZilla or SCP.

Shared hosting environments present a similar workflow, where developers often rely on FTP or SFTP clients to transfer files manually.

While existing tools can handle file transfers, repeating the same deployment process can become tedious, especially when only a handful of files have changed. It also becomes harder to maintain a consistent, repeatable deployment workflow across multiple projects and servers.

**SshDeploy was created to simplify this process.**

It provides a command-line workflow for synchronizing local deployment directories with remote destinations over SSH. Rather than uploading everything on every deployment, it identifies new and modified files, transfers only what needs updating, and preserves files that already exist on the server but are not present in the local source.

## Goals

- Simplify deployments to Windows VPS, IIS and SSH-accessible hosting environments.
- Support incremental file synchronization to reduce unnecessary uploads.
- Provide reusable server profiles for managing multiple deployment targets.
- Preserve remote-only files and avoid automatic deletion.
- Support key-based SSH authentication.
- Remain independent of application frameworks, languages and build tools.
- Provide a repeatable deployment workflow that can be used manually or automated through scripts.

## Scope

SshDeploy handles **file deployment and synchronization**. It does not build, compile or publish applications.

Developers are responsible for preparing their deployment directory using their preferred tools. SshDeploy takes that directory and transfers the necessary files to the configured remote destination.


