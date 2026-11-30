# Land

Unity 项目，编辑器版本：`6000.3.29f1`。

## 在其他电脑打开

1. 安装 Git 和 Unity Hub，通过 Unity Hub 安装 Unity `6000.3.29f1`。
2. 克隆仓库：

   ```sh
   git clone https://github.com/xiaoxiaoxiaoomayi/Land.git
   ```

3. 在 Unity Hub 中选择“添加项目”，选择克隆得到的 `Land` 文件夹。
4. 打开项目，等待 Unity 下载依赖并导入资源。

仓库保留 `Assets`（含 `.meta` 文件）、`Packages` 和 `ProjectSettings`。
`Library`、`Temp`、`Logs` 等生成目录由 Unity 自动创建。

## 日常同步

开始工作前，在项目目录执行：

```sh
git pull --ff-only
```

完成修改后，保存 Unity 中的场景和资源，再提交并上传：

```sh
git add .
git commit -m "描述本次修改"
git push
```

更换电脑前先完成提交和上传；另一台电脑开始工作前先拉取。
